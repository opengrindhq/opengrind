class Solution {
public:
    vector<int> dailyTemperatures(vector<int>& temperatures) {
        int n = temperatures.size();
        vector<int> answer(n, 0);
        vector<int> waiting;  // days still waiting for a warmer day; the coldest is on top
        for (int i = 0; i < n; i++) {
            while (!waiting.empty() && temperatures[waiting.back()] < temperatures[i]) {
                int j = waiting.back();
                waiting.pop_back();
                answer[j] = i - j;
            }
            waiting.push_back(i);
        }
        return answer;
    }
};
