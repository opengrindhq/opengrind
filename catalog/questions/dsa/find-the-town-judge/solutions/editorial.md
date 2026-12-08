## Check each resident against all pairs

For each label from 1 to n, scan the trust list to see whether this resident trusts anyone. If they do not, scan it again to count how many people trust them. A count of n - 1 means they are the judge. This is correct, and each check is easy to explain. It takes O(n · m) time for n residents and m pairs, and O(1) extra space. At the limits of a thousand residents and ten thousand pairs, that can reach about twenty million steps, so it is correct but does far more work than it needs.

## Count trusts given and received

Read the pairs once. For each resident, keep two numbers: how many they trust, and how many trust them. Then check each label. The judge is the one with no trust given and n - 1 trust received. Two conditions on two numbers, found in one pass. This takes O(n + m) time and O(n) space.

Walk through example-1, n = 4 and trust = [[1, 3], [1, 4], [2, 3], [2, 4], [4, 3]]. Residents 1 and 2 each trust two people, 4 trusts one, and 3 trusts nobody. Resident 3 is trusted by three people (1, 2 and 4), which is n - 1. So 3 is the judge. Resident 4 is trusted by two people and trusts 3, so it is not.
