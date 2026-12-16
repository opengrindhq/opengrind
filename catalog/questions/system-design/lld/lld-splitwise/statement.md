Design the core of an app where friends share expenses. Whoever pays for something logs it and says who shares it. The app says who owes whom, to the cent, takes an expense back when it was a mistake, and suggests how everyone can settle up in a few payments.

Money is whole cents. An expense is split equally, by typed amounts or by percentages, and the shares always add up to the amount. Cents left over by a division go one each to the first people listed, skipping anyone at 0 percent. All the balances always add up to 0.

Say which classes and interfaces you would write for users, groups, expenses and splits. Say where a new way to split goes, how balances become fewer payments, and how a deleted expense leaves nothing behind.

Your code stands behind one class, `ExpenseBook`. A name exists once an expense uses it. Ids count up from 1 and are never used again. Nothing throws: an expense that makes no sense changes nothing and answers -1, and deleting one that isn't there answers false. A suggested payment is a line such as `Lena pays Theo 640`.
