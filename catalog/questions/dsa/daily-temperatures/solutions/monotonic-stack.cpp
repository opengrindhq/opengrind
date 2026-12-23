class Solution {
public:
    vector<int> dailyTemperatures(vector<int>& temperatures) {
        int n = temperatures.size();
        vector<int> answer(n, 0);
        vector<int> stack;  // days still waiting for a warmer day; the coldest is on top
        for (int i = 0; i < n; i++) {
            int t = temperatures[i];
            while (!stack.empty() && temperatures[stack.back()] < t) {
                int j = stack.back();
                stack.pop_back();
                int wait = i - j;
                answer[j] = wait;
            }
            stack.push_back(i);
        }
        return answer;
    }
};
