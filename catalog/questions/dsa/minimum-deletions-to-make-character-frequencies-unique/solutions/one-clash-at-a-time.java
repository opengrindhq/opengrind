class Solution {
    private int[] findClash(int[] counts) {
        for (int lower = 0; lower < counts.length; lower++) {
            for (int keep = 0; keep < lower; keep++) {
                if (counts[lower] > 0 && counts[lower] == counts[keep]) {
                    return new int[] {keep, lower};
                }
            }
        }
        return new int[] {-1, -1};
    }

    public int minDeletions(String s) {
        int[] counts = new int[26];
        for (int i = 0; i < s.length(); i++) {
            counts[s.charAt(i) - 'a']++;
        }
        int deletions = 0;
        while (true) {
            int lower = findClash(counts)[1];
            if (lower == -1) {
                break;
            }
            counts[lower]--;
            deletions++;
        }
        return deletions;
    }
}
