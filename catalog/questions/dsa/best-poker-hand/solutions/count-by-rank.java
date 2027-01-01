class Solution {
    public String bestHand(int[] ranks, char[] suits) {
        Set<Character> distinctSuits = new HashSet<>();
        for (char suit : suits) distinctSuits.add(suit);
        if (distinctSuits.size() == 1) return "Flush";
        Map<Integer, Integer> counts = new HashMap<>();
        int most = 0;
        for (int rank : ranks) {
            int count = counts.getOrDefault(rank, 0) + 1;
            counts.put(rank, count);
            most = Math.max(most, count); // the biggest group of one rank so far
        }
        if (most >= 3) return "Three of a Kind";
        if (most == 2) return "Pair";
        return "High Card";
    }
}
