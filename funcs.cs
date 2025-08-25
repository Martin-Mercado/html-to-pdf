   
      private PdfDocument GeneratePDF(string htmlContent, string destinationPath)
      {

          HtmlToPdf converter = new HtmlToPdf();

          converter.Options.PdfPageSize = PdfPageSize.A4;
          converter.Options.PdfPageOrientation = PdfPageOrientation.Portrait;
          converter.Options.MarginLeft = 20;
          converter.Options.MarginRight = 20;
          converter.Options.MarginTop = 20;
          converter.Options.MarginBottom = 30;
          converter.Options.KeepImagesTogether = true;
          converter.Options.KeepTextsTogether = true;



          PdfDocument doc = converter.ConvertHtmlString(htmlContent);



          return doc;
      }

      

     
      public void SavePDF(PdfDocument pdfDocument, string PdfFilePath)
      {
          try
          {
              pdfDocument.Save(PdfFilePath);
          }
          catch
          {
          }
          finally
          {
              pdfDocument.Close();
          }
      }
