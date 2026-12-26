class Solution {
    public boolean checkIfPangram(String sentence) {
        boolean[] seen = new boolean[26];
        int count = 0;
        for (char letter : sentence.toCharArray()) {
            int slot = letter - 'a';
            if (!seen[slot]) {
                seen[slot] = true;
                count++;
            }
        }
        return count == 26;
    }
}
