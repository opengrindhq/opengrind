class Solution {
    public String[] findRestaurant(String[] list1, String[] list2) {
        int best = Integer.MAX_VALUE;
        List<String> result = new ArrayList<>();
        for (int i = 0; i < list1.length; i++) {
            String first = list1[i];
            for (int j = 0; j < list2.length; j++) {
                String second = list2[j];
                if (!first.equals(second)) continue;
                int total = i + j;
                if (total < best) {
                    best = total;
                    result.clear();
                    result.add(first);
                } else if (total == best) {
                    result.add(first);
                }
            }
        }
        return result.toArray(new String[0]);
    }
}
