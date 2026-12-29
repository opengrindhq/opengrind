class Solution {
    public boolean maxSubstringLength(String s, int k) {
        if (k == 0) return true;
        int n = s.length();
        int[] first = new int[26];
        int[] last = new int[26];
        Arrays.fill(first, -1);
        for (int i = 0; i < n; i++) {
            int c = s.charAt(i) - 'a';
            if (first[c] < 0) first[c] = i;
            last[c] = i;
        }
        List<int[]> pieces = new ArrayList<>();
        for (int start = 0; start < n; start++) {
            if (first[s.charAt(start) - 'a'] != start) continue;
            int end = last[s.charAt(start) - 'a'];
            boolean valid = true;
            for (int pos = start; pos <= end; pos++) {
                int letter = s.charAt(pos) - 'a';
                if (first[letter] < start) {
                    valid = false;
                    break;
                }
                end = Math.max(end, last[letter]);
            }
            if (valid && !(start == 0 && end == n - 1)) pieces.add(new int[] {end, start});
        }
        pieces.sort((a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]));
        int count = 0, lastEnd = -1;
        for (int[] piece : pieces) {
            if (piece[1] > lastEnd) {
                count++;
                lastEnd = piece[0];
            }
        }
        return count >= k;
    }
}
