#include <deque>
#include <unordered_map>
#include <vector>
using namespace std;

class FirstUnique {
    // Every value in arrival order; a repeated value is dropped from the front when it gets there.
    deque<int> line;
    unordered_map<int, int> count;

public:
    FirstUnique(vector<int>& nums) {
        for (int value : nums) add(value);
    }

    int showFirstUnique() {
        while (!line.empty() && count[line.front()] > 1) {
            line.pop_front();  // a repeat never becomes unique again
        }
        return line.empty() ? -1 : line.front();
    }

    void add(int value) {
        count[value]++;
        line.push_back(value);
    }
};
