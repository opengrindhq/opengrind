class Solution {
    public boolean checkInclusion(String s1, String s2) {
        int size = s1.length(), n = s2.length();
        char[] target = s1.toCharArray();
        Arrays.sort(target);
        for (int start = 0; start <= n - size; start++) {
            char[] block = s2.substring(start, start + size).toCharArray();
            Arrays.sort(block);
            if (Arrays.equals(block, target)) return true;
        }
        return false;
    }
}
