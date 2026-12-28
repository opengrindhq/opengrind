class Solution {
    public String smallestBaseSegment(int segmentSize, String missingData) {
        int[] counts = new int[26];
        for (char ch : missingData.toCharArray()) counts[ch - 'a']++;
        int distinct = 0;
        for (int c : counts) if (c > 0) distinct++;
        if (distinct > segmentSize) return "-1";
        int lo = 1, hi = missingData.length();
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            long total = 0;
            for (int c : counts) {
                int share = (c + mid - 1) / mid;
                total += share;
            }
            if (total <= segmentSize) hi = mid; else lo = mid + 1;
        }
        int[] need = new int[26];
        long spare = segmentSize;
        for (int i = 0; i < 26; i++) {
            need[i] = (counts[i] + lo - 1) / lo;
            spare -= need[i];
        }
        StringBuilder out = new StringBuilder();
        for (int pos = 0; pos < segmentSize; pos++) {
            char letter = 'a';
            if (spare > 0 || need[0] > 0) {
                if (need[0] > 0) need[0]--; else spare--;
            } else {
                int i = 0;
                while (need[i] == 0) i++;
                letter = (char) ('a' + i);
                need[i]--;
            }
            out.append(letter);
        }
        return out.toString();
    }
}
