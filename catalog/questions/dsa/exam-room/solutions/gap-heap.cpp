#include <functional>
#include <iterator>
#include <queue>
#include <set>
#include <tuple>
#include <utility>
using namespace std;

class ExamRoom {
    int n;
    set<int> students;                  // seats taken, in order
    // Open gaps as (left, right); -1 and n stand for the two walls of the row.
    set<pair<int, int>> live;
    // Candidate gaps as (-distance, seat, left, right): most distance first, then lowest seat.
    priority_queue<tuple<int, int, int, int>, vector<tuple<int, int, int, int>>,
                   greater<tuple<int, int, int, int>>> heap;

    void offer(int left, int right) {
        if (left == -1 && right == n) return;
        int seat, dist;
        if (left == -1) {
            if (right == 0) return;
            seat = 0;
            dist = right;
        } else if (right == n) {
            if (left == n - 1) return;
            seat = n - 1;
            dist = n - 1 - left;
        } else {
            if (right - left < 2) return;
            dist = (right - left) / 2;
            seat = left + dist;
        }
        live.insert({left, right});
        heap.push(make_tuple(-dist, seat, left, right));
    }

public:
    ExamRoom(int n) : n(n) {}

    int seat() {
        int left = -1, right = n, p = 0;
        if (!students.empty()) {
            while (true) {
                tuple<int, int, int, int> top = heap.top();
                heap.pop();
                if (live.count({get<2>(top), get<3>(top)})) {
                    left = get<2>(top);
                    right = get<3>(top);
                    p = get<1>(top);
                    break;
                }
            }
            live.erase({left, right});
        }
        students.insert(p);
        offer(left, p);
        offer(p, right);
        return p;
    }

    void leave(int p) {
        auto it = students.find(p);
        int left = -1, right = n;
        if (it != students.begin()) left = *prev(it);
        if (next(it) != students.end()) right = *next(it);
        students.erase(it);
        live.erase({left, p});
        live.erase({p, right});
        offer(left, right);
    }
};
