class Solution {
    public List<String> sortPeople(String[] names, int[] heights) {
        Integer[] order = new Integer[names.length];
        for (int i = 0; i < order.length; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> heights[b] - heights[a]);
        List<String> result = new ArrayList<>();
        for (int i : order) result.add(names[i]);
        return result;
    }
}
