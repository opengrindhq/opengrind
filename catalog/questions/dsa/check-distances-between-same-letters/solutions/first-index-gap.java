class Solution {
    public boolean checkDistances(String s, int[] distance) {
        int[] first = new int[26];
        Arrays.fill(first, -1);
        for (int i = 0; i < s.length(); i++) {
            int k = s.charAt(i) - 'a';
            if (first[k] == -1) {
                first[k] = i;
            } else if (i - first[k] - 1 != distance[k]) {
                return false;
            }
        }
        return true;
    }
}
