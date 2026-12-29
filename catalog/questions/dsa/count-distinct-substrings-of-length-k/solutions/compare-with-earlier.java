class Solution {
    public int countDistinctSubstrings(String password, int k) {
        int count = 0;
        for (int i = 0; i + k <= password.length(); i++) {
            int end = i + k;
            String piece = password.substring(i, end);
            int twin = -1;
            for (int j = 0; j < i; j++) {
                if (password.startsWith(piece, j)) {
                    twin = j;
                    break;
                }
            }
            if (twin == -1) {
                count++;
            }
        }
        return count;
    }
}
