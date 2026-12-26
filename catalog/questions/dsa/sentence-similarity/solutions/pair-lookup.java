class Solution {
    public boolean areSentencesSimilar(String[] sentence1, String[] sentence2, String[][] similarPairs) {
        if (sentence1.length != sentence2.length) return false;
        // Words hold only letters, so a space joins two of them safely.
        Set<String> similar = new HashSet<>();
        for (String[] listed : similarPairs) {
            String x = listed[0];
            String y = listed[1];
            similar.add(x + " " + y);
            similar.add(y + " " + x);
        }
        for (int i = 0; i < sentence1.length; i++) {
            String a = sentence1[i];
            String b = sentence2[i];
            String pair = a + " " + b;
            if (!a.equals(b) && !similar.contains(pair)) return false;
        }
        return true;
    }
}
