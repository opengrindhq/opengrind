class Solution {
    public int strongPasswordChecker(String password) {
        int n = password.length();
        boolean lower = false, upper = false, digit = false;
        for (char c : password.toCharArray()) {
            if (Character.isLowerCase(c)) lower = true;
            if (Character.isUpperCase(c)) upper = true;
            if (Character.isDigit(c)) digit = true;
        }
        int missing = 3 - (lower ? 1 : 0) - (upper ? 1 : 0) - (digit ? 1 : 0);
        List<Integer> stretches = new ArrayList<>();  // lengths of runs of three or more equal characters
        for (int i = 0; i < n; ) {
            int j = i;
            while (j < n && password.charAt(j) == password.charAt(i)) j++;
            if (j - i >= 3) stretches.add(j - i);
            i = j;
        }
        if (n < 6) return Math.max(6 - n, missing);
        int replace = 0;  // replacements the stretches need
        for (int L : stretches) replace += L / 3;
        if (n <= 20) return Math.max(missing, replace);
        int extra = n - 20;  // deletions the length forces
        // Cheapest first: 1 deletion for remainder 0, 2 for remainder 1, 3 otherwise.
        int[] costs = {1, 2, 3};
        for (int r = 0; r < 3; r++) {
            for (int idx = 0; idx < stretches.size(); idx++) {
                int L = stretches.get(idx);
                if (L % 3 == r && extra >= costs[r]) {
                    extra -= costs[r];
                    stretches.set(idx, L - costs[r]);
                    replace--;
                }
            }
        }
        // Once those are used up, every three more deletions save one more replacement.
        replace -= Math.min(extra / 3, replace);
        return (n - 20) + Math.max(missing, replace);
    }
}
