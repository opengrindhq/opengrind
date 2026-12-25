class Solution {
    public boolean checkIfPangram(String sentence) {
        for (char letter = 'a'; letter <= 'z'; letter++) {
            if (sentence.indexOf(letter) == -1) {
                return false;
            }
        }
        return true;
    }
}
