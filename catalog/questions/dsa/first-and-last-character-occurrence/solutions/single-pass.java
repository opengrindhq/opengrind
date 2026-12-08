class Solution {
    public int[] firstLast(String s, char c) {
        int first = -1, last = -1;
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == c) {
                if (first < 0) first = i;
                last = i;
            }
        }
        if (first < 0) return new int[0];
        return new int[]{first, last};
    }
}
