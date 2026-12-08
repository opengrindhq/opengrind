A library system has several branches. Each row of `branches` is one branch, and no two branches have the same name. Each row of `librarians` is one librarian. `branch_id` says which branch that librarian works at, and it always matches a row of `branches`. `annual_pay` is their yearly pay in whole pounds. A librarian works at exactly one branch, and two librarians can have the same name. A branch can have no librarians at all. No column can hold NULL.

For each branch, look at the different pay amounts its librarians earn, and take the three highest of those amounts. Two librarians on the same amount count as one amount here. Return every librarian of that branch whose pay is one of those three amounts, so librarians who share an amount are all returned. If a branch has fewer than three different amounts, every one of its librarians is returned. A branch with no librarians does not appear in the result.

For each librarian returned, give the branch name, the librarian's name and the pay.

## Output

Three columns, in this order: `branch_name`, `librarian_name` (the librarian's `full_name`) and `annual_pay`. Order the rows by `branch_name` from A to Z, then by `annual_pay` from highest to lowest, then by `librarian_name` from A to Z.
