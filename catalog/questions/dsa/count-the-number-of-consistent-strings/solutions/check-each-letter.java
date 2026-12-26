class Solution {
    public int countConsistentStrings(String allowed, String[] words) {
        int count = 0;
        for (String word : words) {
            boolean good = true;
            for (char letter : word.toCharArray()) {
                if (allowed.indexOf(letter) < 0) {
                    good = false;
                    break;
                }
            }
            if (good) count++;
        }
        return count;
    }
}
