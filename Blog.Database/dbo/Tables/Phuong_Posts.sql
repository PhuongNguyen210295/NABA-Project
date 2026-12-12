CREATE TABLE [dbo].[Phuong_Posts]
(
    [PostId] INT NOT NULL PRIMARY KEY IDENTITY,
    [Title] NVARCHAR(256) NOT NULL,
    [Content] NVARCHAR(MAX) NOT NULL,
    [UserId] NVARCHAR(128) NOT NULL
        CONSTRAINT [FK_Phuong_Posts_Phuong_User] REFERENCES [dbo].[Phuong_User]([UserId]),
    [Created] DATETIME2 NOT NULL DEFAULT GETUTCDATE()
)
