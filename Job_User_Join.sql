Select UserId, Job_listingId, Title  Title from tblJob_Listing jl 
join tblJob_User ju on jl.Id = ju.Id 
where UserId = 6;