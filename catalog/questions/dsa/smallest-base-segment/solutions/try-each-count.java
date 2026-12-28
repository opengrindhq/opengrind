class Solution {
    public String smallestBaseSegment(int segmentSize, String missingData) {
        int[] counts = new int[26];
        for (char ch : missingData.toCharArray()) counts[ch - 'a']++;
        int letters = 0;
        for (int c : counts) if (c > 0) letters++;
        if (letters > segmentSize) return "-1";

        int copies = 0;
        int total = segmentSize + 1;
        StringBuilder must = new StringBuilder();
        while (total > segmentSize) {
            copies++;
            must.setLength(0);
            for (int i = 0; i < 26; i++) {
                // What one copy must hold: the count split over the copies, rounded up.
                int share = (counts[i] + copies - 1) / copies;
                for (int n = 0; n < share; n++) must.append((char) ('a' + i));
            }
            total = must.length();
        }
        return "a".repeat(segmentSize - total) + must;
    }
}
