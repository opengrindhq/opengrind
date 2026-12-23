class Solution {
    private boolean isParent(String shorter, String longer) {
        if (shorter.length() != longer.length() - 1) return false;
        for (int i = 0; i < longer.length(); i++) {
            if ((longer.substring(0, i) + longer.substring(i + 1)).equals(shorter)) return true;
        }
        return false;
    }

    public int longestStrChain(String[] words) {
        // Each different word once, shortest first.
        List<String> ordered = new ArrayList<>(new LinkedHashSet<>(Arrays.asList(words)));
        ordered.sort(Comparator.comparingInt(String::length));
        Map<String, Integer> best = new HashMap<>();
        int answer = 0;
        for (String word : ordered) {
            List<String> parents = new ArrayList<>();
            for (String other : ordered) {
                if (isParent(other, word)) parents.add(other);
            }
            int top = 1;
            for (String parent : parents) {
                top = Math.max(top, best.get(parent) + 1);
            }
            best.put(word, top);
            answer = Math.max(answer, top);
        }
        return answer;
    }
}
