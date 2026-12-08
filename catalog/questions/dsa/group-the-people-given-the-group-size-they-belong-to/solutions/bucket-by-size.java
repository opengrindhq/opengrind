class Solution {
    public List<List<Integer>> groupThePeople(int[] groupSizes) {
        List<List<Integer>> groups = new ArrayList<>();
        // piles.get(s) holds the people still waiting for a group of size s.
        Map<Integer, List<Integer>> piles = new HashMap<>();
        for (int person = 0; person < groupSizes.length; person++) {
            int size = groupSizes[person];
            List<Integer> pile = piles.computeIfAbsent(size, k -> new ArrayList<>());
            pile.add(person);
            if (pile.size() == size) {
                groups.add(pile);
                piles.put(size, new ArrayList<>());
            }
        }
        return groups;
    }
}
