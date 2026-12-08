class Solution {
    public boolean checkIfPangram(String sentence) {
        boolean[] seen = new boolean[26];
        int count = 0;
        for (char c : sentence.toCharArray()) {
            int k = c - 'a';
            if (!seen[k]) {
                seen[k] = true;
                count++;
            }
        }
        return count == 26;
    }
}
