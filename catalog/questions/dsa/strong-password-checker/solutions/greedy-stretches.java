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
        for (int L : stretches) {
            int breaks = L / 3;  // every third character of the stretch
            replace += breaks;
        }
        if (n <= 20) return Math.max(missing, replace);
        int forced = n - 20;  // deletions the length forces
        int extra = forced;  // the ones not spent yet
        // Every replacement saved is worth the same, so pay for the cheapest ones first.
        for (int cost = 1; cost <= 3; cost++) {
            for (int idx = 0; idx < stretches.size(); idx++) {
                int L = stretches.get(idx);
                int need = L % 3 + 1;  // deletions that take its last replacement away
                if (need == cost && extra >= cost) {
                    extra -= cost;
                    stretches.set(idx, L - cost);
                    replace--;
                }
            }
        }
        // Once those are used up, every three more deletions save one more replacement.
        replace -= Math.min(extra / 3, replace);
        return forced + Math.max(missing, replace);
    }
}
