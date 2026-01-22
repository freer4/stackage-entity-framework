# StackageEntityFramework

Install package

Extend models using ModelBase.

Extend services using ServiceBase<{Model}>.

Extend controller using ControllerBase<{Model}, {Service}>.

Setup exporting to wherever you want your front-end model files to live:

```
if (builder.Environment.IsDevelopment())
{
    ModelExport.ExportDataObjects("../../path/to/js-models");
}
```
TODO This is an early version of the readme