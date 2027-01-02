class Solution {
    public String capitalOf(String[] states, String[] capitals, String state) {
        Map<String, String> lookup = new HashMap<>();
        for (int i = 0; i < states.length; i++) {
            lookup.put(states[i], capitals[i]);
        }
        String capital = lookup.get(state);
        return capital;
    }
}
