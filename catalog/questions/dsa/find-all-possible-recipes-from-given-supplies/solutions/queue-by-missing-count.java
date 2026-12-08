class Solution {
    public List<String> findAllRecipes(String[] recipes, List<List<String>> ingredients, String[] supplies) {
        Map<String, Integer> missing = new HashMap<>();
        Map<String, List<String>> neededBy = new HashMap<>();
        for (int i = 0; i < recipes.length; i++) {
            missing.put(recipes[i], ingredients.get(i).size());
            for (String item : ingredients.get(i)) {
                neededBy.computeIfAbsent(item, k -> new ArrayList<>()).add(recipes[i]);
            }
        }
        Deque<String> ready = new ArrayDeque<>(Arrays.asList(supplies));
        List<String> made = new ArrayList<>();
        while (!ready.isEmpty()) {
            String item = ready.poll();
            for (String dish : neededBy.getOrDefault(item, new ArrayList<>())) {
                int left = missing.get(dish) - 1;
                missing.put(dish, left);
                if (left == 0) {
                    made.add(dish);
                    ready.add(dish);
                }
            }
        }
        return made;
    }
}
