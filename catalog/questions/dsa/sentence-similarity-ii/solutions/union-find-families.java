class Solution {
    private Map<String, String> parent;

    public boolean areSentencesSimilar(String[] sentence1, String[] sentence2, String[][] similarPairs) {
        if (sentence1.length != sentence2.length) return false;
        parent = new HashMap<>();
        for (String[] pair : similarPairs) {
            String rx = find(pair[0]);
            String ry = find(pair[1]);
            parent.put(rx, ry);
        }
        for (int i = 0; i < sentence1.length; i++) {
            if (!sentence1[i].equals(sentence2[i]) && !find(sentence1[i]).equals(find(sentence2[i])))
                return false;
        }
        return true;
    }

    private String find(String word) {
        parent.putIfAbsent(word, word);
        String w = word;
        while (!parent.get(w).equals(w)) {
            parent.put(w, parent.get(parent.get(w)));
            w = parent.get(w);
        }
        return w;
    }
}
