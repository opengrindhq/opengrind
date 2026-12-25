class Solution {
    public boolean arrayStringsAreEqual(String[] word1, String[] word2) {
        StringBuilder text1 = new StringBuilder(), text2 = new StringBuilder();
        for (String piece : word1) text1.append(piece);
        for (String piece : word2) text2.append(piece);
        boolean same = text1.toString().equals(text2.toString());
        return same;
    }
}
