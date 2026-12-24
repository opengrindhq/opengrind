#include <algorithm>
#include <vector>
using namespace std;

class ExamRoom {
    int n;
    vector<int> students;   // seats taken, ascending

public:
    ExamRoom(int n) : n(n) {}

    int seat() {
        const vector<int>& s = students;
        int p = 0;
        if (!s.empty()) {
            int best = -1;
            p = -1;
            if (s.front() > 0) {
                best = s.front();
                p = 0;
            }
            for (size_t i = 0; i + 1 < s.size(); i++) {
                int a = s[i], b = s[i + 1];
                int dist = (b - a) / 2;   // the middle seat, this far from the nearer student
                int mid = a + dist;
                if (b - a >= 2 && dist > best) {
                    best = dist;
                    p = mid;
                }
            }
            if (s.back() < n - 1 && n - 1 - s.back() > best) p = n - 1;
        }
        students.insert(lower_bound(students.begin(), students.end(), p), p);
        return p;
    }

    void leave(int p) {
        students.erase(lower_bound(students.begin(), students.end(), p));
    }
};
