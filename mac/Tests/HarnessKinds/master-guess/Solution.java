class Solution {
    public void findSecret(String[] words, Master master) {
        for (String w : words) {
            if (master.guess(w) == w.length()) return;
        }
    }
}
