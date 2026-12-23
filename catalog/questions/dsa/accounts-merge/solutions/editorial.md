## Merge every group an account touches

The name can't tell us who owns an account, because two people may share it. Only shared emails can. The hard part is that one new account may link people we had counted as separate.

Read the accounts one at a time and keep a list of groups. A group holds all the emails found so far for one person. For each account, find every group that shares an email with it. The account belongs to one person, so all those groups are that person too. Replace them with one group, and add the account's own emails.

The picture below runs this on the fourth example. Watch the last account: it touches two groups at once.

<figure data-figure="touched"></figure>

It is tempting to stop at the first group that matches. The next picture does that on the same accounts, and the last step goes wrong. The hidden test `bridge-trap` catches this mistake.

<figure data-figure="first-match"></figure>

### Cost

Each account checks its emails against every group. With N accounts and E email entries in total, that is O(N × E) time, plus the final sort. The groups hold each email once, so space is O(E). A thousand accounts is fine, but the work grows with every group we keep. An account should not have to ask all of them.

## Join emails by their roots

An email can tell us its group directly, if each email keeps an arrow to another email in its group. Follow the arrows until they stop. The email at the end is the root, and it stands for the whole group. Two emails are in the same group exactly when they lead to the same root.

Now joining two groups takes one new arrow, from one root to the other. No email has to be moved. This structure is called union-find, or a disjoint set.

For each account, join every email to the account's first email. That is enough: if all of them share a root with the first, they share it with each other. An email seen in an earlier account brings its whole old group along, because we find its root and move that.

The picture below reads the fourth example, one email per step. Watch `z2@k.io` and `z4@k.io` in the last account. Each one pulls in a group.

<figure data-figure="join"></figure>

At the end, find the root of each email and collect the emails by root. Sort each group and put the owner's name in front.

### Why it's correct

Every join is between two emails of one account, so it never mixes two people. And every account's emails end up under one root, so any chain of shared emails does too. The order of the accounts doesn't matter.

Point the root, not the email. If `z2@k.io` alone moved to the new group, `z1@k.io` would stay behind. And never join by name: `same-name-trap` has two people called Priya.

### Cost

While following arrows, the code also shortens the path: each email it passes skips ahead one place. That keeps the paths short, so finding all the roots costs at most O(E log E). Sorting the emails costs O(E log E) as well, and that is the total. The arrows, the owners and the groups each hold one entry per email, so space is O(E).
