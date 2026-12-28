class Solution {
    public boolean canTransform(String source, String target) {
        if (source.length() != target.length()) return false;
        int[] needed = new int[26];
        Arrays.fill(needed, -1);
        for (int i = 0; i < source.length(); i++) {
            int a = source.charAt(i) - 'a', b = target.charAt(i) - 'a';
            if (needed[a] == -1) needed[a] = b;
            else if (needed[a] != b) return false;
        }
        if (source.equals(target)) return true;
        boolean[] used = new boolean[26];
        int distinct = 0;
        for (int i = 0; i < target.length(); i++) {
            int b = target.charAt(i) - 'a';
            if (!used[b]) {
                used[b] = true;
                distinct++;
            }
        }
        int spare = 26 - distinct;
        return spare > 0;
    }
}
