class Solution {
    public boolean validWordSquare(String[] words) {
        int n = words.length;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < words[i].length(); j++) {
                if (j >= n || i >= words[j].length() || words[j].charAt(i) != words[i].charAt(j)) return false;
            }
        }
        return true;
    }
}
