class Solution {
    record Pair(int height, String name) {}

    public List<String> sortPeople(String[] names, int[] heights) {
        List<Pair> pairs = new ArrayList<>();
        for (int i = 0; i < names.length; i++) pairs.add(new Pair(heights[i], names[i]));
        // The height decides the place, and the name moves with it.
        pairs.sort((a, b) -> b.height() - a.height());
        List<String> result = new ArrayList<>();
        for (Pair pair : pairs) result.add(pair.name());
        return result;
    }
}
