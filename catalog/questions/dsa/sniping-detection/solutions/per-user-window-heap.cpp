#include <deque>
#include <functional>
#include <queue>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> snipingDetection(vector<int>& user_ids, vector<int>& timestamps, int k, int w) {
        unordered_map<int, deque<int>> windows;
        priority_queue<int, vector<int>, greater<int>> heap;
        vector<vector<int>> out;
        for (size_t i = 0; i < user_ids.size(); i++) {
            int uid = user_ids[i], t = timestamps[i];
            deque<int>& dq = windows[uid];
            dq.push_back(t);
            while (!dq.empty() && dq.front() <= t - w) dq.pop_front();
            if ((int)dq.size() >= k) heap.push(uid);
            int answer = -1;
            while (!heap.empty()) {
                int top = heap.top();
                deque<int>& d = windows[top];
                while (!d.empty() && d.front() <= t - w) d.pop_front();
                if ((int)d.size() >= k) {
                    answer = top;
                    break;
                }
                heap.pop();
            }
            out.push_back({(int)dq.size() >= k ? 1 : 0, answer});
        }
        return out;
    }
};
