class Solution {
    public int shortestWay(String source, String target) {
        int m = target.length();
        int none = m + 1;  // more pieces than any real answer: no way found
        int[] rest = new int[m + 1];  // rest[k]: the fewest pieces for target from k on
        Arrays.fill(rest, none);
        rest[m] = 0;
        for (int start = m - 1; start >= 0; start--) {
            int end = start;
            for (int i = 0; i < source.length(); i++) {
                char ch = source.charAt(i);
                if (end < m && ch == target.charAt(end)) {
                    end++;
                    rest[start] = Math.min(rest[start], 1 + rest[end]);
                }
            }
        }
        return rest[0] < none ? rest[0] : -1;
    }
}
