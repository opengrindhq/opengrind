#include <deque>
#include <functional>
#include <queue>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> snipingDetection(vector<int>& user_ids, vector<int>& timestamps, int k, int w) {
        unordered_map<int, deque<int>> windows;  // user -> the times of their recent bids
        priority_queue<int, vector<int>, greater<int>> heap;  // users who may qualify, smallest ID in front
        vector<vector<int>> out;
        for (size_t i = 0; i < user_ids.size(); i++) {
            int uid = user_ids[i], t = timestamps[i];
            int cutoff = t - w;  // a bid at or before this time no longer counts
            deque<int>& mine = windows[uid];
            mine.push_back(t);
            while (!mine.empty() && mine.front() <= cutoff) mine.pop_front();
            int qualifies = (int)mine.size() >= k ? 1 : 0;
            if (qualifies) heap.push(uid);
            int smallest = -1;
            while (!heap.empty()) {
                int front = heap.top();
                deque<int>& times = windows[front];
                while (!times.empty() && times.front() <= cutoff) times.pop_front();
                int live = (int)times.size();
                if (live >= k) {
                    smallest = front;
                    break;
                }
                heap.pop();
            }
            out.push_back({qualifies, smallest});
        }
        return out;
    }
};
