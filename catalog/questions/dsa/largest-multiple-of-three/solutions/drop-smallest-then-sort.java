class Solution {
    public String largestMultipleOfThree(int[] digits) {
        int[] count = new int[10];
        int total = 0;
        for (int d : digits) {
            count[d]++;
            total += d;
        }
        int need = total % 3;
        // Dropping one digit keeps more digits, so try that first.
        if (need != 0 && !dropSmallest(count, need, 1) && !dropSmallest(count, 3 - need, 2)) {
            return "";
        }
        StringBuilder kept = new StringBuilder();
        for (int d = 9; d >= 0; d--) {
            for (int i = 0; i < count[d]; i++) {
                kept.append((char) ('0' + d));
            }
        }
        if (kept.length() == 0) return "";
        return kept.charAt(0) == '0' ? "0" : kept.toString();
    }

    // Remove the howMany smallest digits whose remainder is residue. False if there are too few.
    private boolean dropSmallest(int[] count, int residue, int howMany) {
        int available = 0;
        for (int d = residue; d <= 9; d += 3) available += count[d];
        if (available < howMany) return false;
        for (int d = residue; d <= 9 && howMany > 0; d += 3) {
            int take = Math.min(count[d], howMany);
            count[d] -= take;
            howMany -= take;
        }
        return true;
    }
}
