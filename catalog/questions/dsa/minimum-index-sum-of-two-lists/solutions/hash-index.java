class Solution {
    public String[] findRestaurant(String[] list1, String[] list2) {
        Map<String, Integer> position = new HashMap<>();
        for (int i = 0; i < list1.length; i++) position.put(list1[i], i);
        int best = Integer.MAX_VALUE;
        List<String> result = new ArrayList<>();
        for (int j = 0; j < list2.length; j++) {
            String name = list2[j];
            int i = position.getOrDefault(name, -1);
            if (i < 0) continue;
            int total = i + j;
            if (total < best) {
                best = total;
                result.clear();
                result.add(name);
            } else if (total == best) {
                result.add(name);
            }
        }
        return result.toArray(new String[0]);
    }
}
