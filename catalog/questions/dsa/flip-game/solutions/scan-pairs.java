class Solution {
    public List<String> generatePossibleNextStates(String currentState) {
        List<String> states = new ArrayList<>();
        for (int i = 0; i + 1 < currentState.length(); i++) {
            if (currentState.charAt(i) == '+' && currentState.charAt(i + 1) == '+') {
                states.add(currentState.substring(0, i) + "--" + currentState.substring(i + 2));
            }
        }
        return states;
    }
}
