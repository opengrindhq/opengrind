class Solution {
    public int largestUnbuyablePrice(int first, int second) {
        List<Boolean> can_make = new ArrayList<>();
        can_make.add(true);
        int price = 0;
        int in_a_row = 0;
        int answer = 0;
        while (in_a_row < first) {
            price++;
            int without_first = price - first;
            int without_second = price - second;
            boolean from_first = without_first >= 0 && can_make.get(without_first);
            boolean from_second = without_second >= 0 && can_make.get(without_second);
            can_make.add(from_first || from_second);
            if (can_make.get(price)) {
                in_a_row++;
            } else {
                in_a_row = 0;
                answer = price;
            }
        }
        return answer;
    }
}
