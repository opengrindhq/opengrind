class Solution {
    public List<String> findAllRecipes(String[] recipes, List<List<String>> ingredients, String[] supplies) {
        Map<String, List<String>> needs = new HashMap<>();
        for (int i = 0; i < recipes.length; i++) needs.put(recipes[i], ingredients.get(i));
        Set<String> have = new HashSet<>(Arrays.asList(supplies));
        List<String> made = new ArrayList<>();
        List<String> todo = Arrays.asList(recipes);
        boolean changed = true;
        while (changed) {
            List<String> took = new ArrayList<>(); // what this sweep makes
            List<String> skipped = new ArrayList<>(); // what this sweep checks and has to leave for the next one
            for (String dish : todo) {
                if (have.containsAll(needs.get(dish))) {
                    have.add(dish);
                    made.add(dish);
                    took.add(dish);
                } else {
                    skipped.add(dish);
                }
            }
            todo = skipped;
            changed = !took.isEmpty(); // a sweep that makes nothing means no later sweep can either
        }
        return made;
    }
}
