#include <vector>
using namespace std;

class Solution {
public:
    int getImportance(vector<Employee*> employees, int id) {
        int total = 0;
        // Ids of the employees still to add.
        vector<int> stack = {id};
        while (!stack.empty()) {
            int taken = stack.back();
            stack.pop_back();
            // Read the list from the top until this id turns up.
            int read = 1;
            while (employees[read - 1]->id != taken) read++;
            Employee* current = employees[read - 1];
            total += current->importance;
            for (int s : current->subordinates) stack.push_back(s);
        }
        return total;
    }
};
