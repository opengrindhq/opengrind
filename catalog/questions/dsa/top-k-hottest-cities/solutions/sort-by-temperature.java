class Solution {
    public List<String> hottestCities(String[] names, int[] temps, int k) {
        // The positions, hottest city first. A position leads to both lists.
        Integer[] order = new Integer[temps.length];
        for (int i = 0; i < order.length; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> Integer.compare(temps[b], temps[a]));
        List<String> result = new ArrayList<>();
        for (int i = 0; i < k; i++) {
            int city = order[i];
            result.add(names[city]);
        }
        return result;
    }
}
