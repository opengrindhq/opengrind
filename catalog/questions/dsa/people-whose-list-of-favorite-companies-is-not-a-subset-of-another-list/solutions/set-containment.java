class Solution {
    public List<Integer> peopleIndexes(List<List<String>> favoriteCompanies) {
        int n = favoriteCompanies.size();
        List<Set<String>> sets = new ArrayList<>();
        for (List<String> companies : favoriteCompanies) {
            sets.add(new HashSet<>(companies));
        }
        List<Integer> result = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            boolean insideOther = false;
            for (int j = 0; j < n && !insideOther; j++) {
                // Lists are all different, so a list inside another one is always strictly smaller.
                if (j == i || sets.get(j).size() <= sets.get(i).size()) continue;
                if (sets.get(j).containsAll(sets.get(i))) insideOther = true;
            }
            if (!insideOther) result.add(i);
        }
        return result;
    }
}
