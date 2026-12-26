class Solution {
    public List<String> sortPeople(String[] names, int[] heights) {
        List<Integer> remaining = new ArrayList<>();  // the positions of the people not placed yet
        for (int i = 0; i < names.length; i++) remaining.add(i);
        List<String> result = new ArrayList<>();
        while (!remaining.isEmpty()) {
            int tallest = remaining.get(0);
            for (int i : remaining) {
                if (heights[i] > heights[tallest]) tallest = i;
            }
            remaining.remove(Integer.valueOf(tallest));
            result.add(names[tallest]);
        }
        return result;
    }
}
