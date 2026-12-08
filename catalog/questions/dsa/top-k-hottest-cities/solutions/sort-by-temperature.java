class Solution {
    public List<String> hottestCities(String[] names, int[] temps, int k) {
        Integer[] order = new Integer[temps.length];
        for (int i = 0; i < order.length; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> Integer.compare(temps[b], temps[a]));
        List<String> result = new ArrayList<>();
        for (int i = 0; i < k; i++) result.add(names[order[i]]);
        return result;
    }
}
