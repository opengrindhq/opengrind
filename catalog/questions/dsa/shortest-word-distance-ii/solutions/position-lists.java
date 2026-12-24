class WordDistance {
    private final Map<String, List<Integer>> positions = new HashMap<>();

    public WordDistance(String[] words) {
        for (int i = 0; i < words.length; i++)
            positions.computeIfAbsent(words[i], k -> new ArrayList<>()).add(i);
    }

    public int shortest(String word1, String word2) {
        List<Integer> places1 = positions.get(word1), places2 = positions.get(word2);
        int best = Integer.MAX_VALUE, i = 0, j = 0;
        while (i < places1.size() && j < places2.size()) {
            int place1 = places1.get(i), place2 = places2.get(j);
            int gap = Math.abs(place1 - place2);
            best = Math.min(best, gap);
            // The earlier place is finished: later places of the other word are only farther from it.
            if (place1 < place2) i++; else j++;
        }
        return best;
    }
}
