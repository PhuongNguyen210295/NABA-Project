CREATE PROCEDURE [dbo].[User_Delete]
	@UserId nvarchar(128)
AS
begin
	set nocount on
	set xact_abort on
	begin transaction
		-- A user's posts go with them, so the foreign key is never violated.
		delete from dbo.Phuong_Posts where UserId = @UserId
		delete from dbo.Phuong_User where UserId = @UserId
	commit transaction
end
