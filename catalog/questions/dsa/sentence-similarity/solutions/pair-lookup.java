class Solution {
    public boolean areSentencesSimilar(String[] sentence1, String[] sentence2, String[][] similarPairs) {
        if (sentence1.length != sentence2.length) return false;
        Set<String> similar = new HashSet<>();
        for (String[] pair : similarPairs) {
            similar.add(pair[0] + " " + pair[1]);
            similar.add(pair[1] + " " + pair[0]);
        }
        for (int i = 0; i < sentence1.length; i++) {
            String a = sentence1[i];
            String b = sentence2[i];
            if (!a.equals(b) && !similar.contains(a + " " + b)) return false;
        }
        return true;
    }
}
