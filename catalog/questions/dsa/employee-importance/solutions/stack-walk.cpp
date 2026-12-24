#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int getImportance(vector<Employee*> employees, int id) {
        unordered_map<int, Employee*> byId;
        for (Employee* e : employees) byId[e->id] = e;
        int total = 0;
        // An explicit stack of ids still to add; no recursion, so long chains of reports are fine.
        vector<int> stack = {id};
        while (!stack.empty()) {
            int taken = stack.back();
            stack.pop_back();
            Employee* current = byId[taken];
            total += current->importance;
            for (int s : current->subordinates) stack.push_back(s);
        }
        return total;
    }
};
