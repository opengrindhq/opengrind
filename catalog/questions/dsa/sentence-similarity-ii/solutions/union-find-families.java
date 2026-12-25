class Solution {
    private Map<String, String> parent;

    public boolean areSentencesSimilar(String[] sentence1, String[] sentence2, String[][] similarPairs) {
        if (sentence1.length != sentence2.length) return false;
        parent = new HashMap<>();
        for (String[] pair : similarPairs) {
            String rootX = find(pair[0]), rootY = find(pair[1]);
            parent.put(rootX, rootY);
        }
        for (int i = 0; i < sentence1.length; i++) {
            String a = sentence1[i], b = sentence2[i];
            if (a.equals(b)) continue;
            String rootA = find(a), rootB = find(b);
            if (!rootA.equals(rootB)) return false;
        }
        return true;
    }

    private String find(String word) {
        parent.putIfAbsent(word, word);  // a new word is a family of its own
        while (!parent.get(word).equals(word)) {
            parent.put(word, parent.get(parent.get(word)));  // halve the path as we go
            word = parent.get(word);
        }
        return word;
    }
}
