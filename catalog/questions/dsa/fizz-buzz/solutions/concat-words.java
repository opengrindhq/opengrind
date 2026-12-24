class Solution {
    public List<String> fizzBuzz(int n) {
        List<String> answer = new ArrayList<>();
        for (int i = 1; i <= n; i++) {
            int rest3 = i % 3;
            int rest5 = i % 5;
            String label = "";
            if (rest3 == 0) {
                label += "Fizz";
            }
            if (rest5 == 0) {
                label += "Buzz";
            }
            answer.add(label.isEmpty() ? String.valueOf(i) : label);
        }
        return answer;
    }
}
