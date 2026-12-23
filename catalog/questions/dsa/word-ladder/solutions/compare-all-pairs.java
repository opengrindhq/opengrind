class Solution {
    private boolean oneApart(String a, String b) {
        int differ = 0;
        for (int k = 0; k < a.length(); k++) {
            if (a.charAt(k) != b.charAt(k)) differ++;
        }
        return differ == 1;
    }

    public int ladderLength(String beginWord, String endWord, String[] wordList) {
        List<String> words = new ArrayList<>();
        words.add(beginWord);
        for (String w : wordList) {
            if (!w.equals(beginWord)) words.add(w);
        }
        int target = words.indexOf(endWord);
        if (target < 0) return 0;
        int count = words.size();
        List<List<Integer>> links = new ArrayList<>();
        for (int i = 0; i < count; i++) links.add(new ArrayList<>());
        for (int i = 0; i < count; i++) {
            for (int j = i + 1; j < count; j++) {
                if (oneApart(words.get(i), words.get(j))) {
                    links.get(i).add(j);
                    links.get(j).add(i);
                }
            }
        }
        int[] steps = new int[count];
        steps[0] = 1;
        Deque<Integer> queue = new ArrayDeque<>();
        queue.add(0);
        while (!queue.isEmpty()) {
            int at = queue.poll();
            if (at == target) return steps[at];
            for (int nxt : links.get(at)) {
                if (steps[nxt] == 0) {
                    steps[nxt] = steps[at] + 1;
                    queue.add(nxt);
                }
            }
        }
        return 0;
    }
}
