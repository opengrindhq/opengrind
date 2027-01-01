class Solution {
    public String bestHand(int[] ranks, char[] suits) {
        Set<Character> distinctSuits = new HashSet<>();
        for (char suit : suits) distinctSuits.add(suit);
        if (distinctSuits.size() == 1) return "Flush";
        int most = 0;
        for (int rank : ranks) {
            int count = 0;
            for (int other : ranks) { // read all the cards again, this one included
                if (other == rank) count++;
            }
            most = Math.max(most, count);
        }
        if (most >= 3) return "Three of a Kind";
        if (most == 2) return "Pair";
        return "High Card";
    }
}
