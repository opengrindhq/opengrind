#include <queue>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class TaskManager {
    unordered_map<int, int> owner;     // task id -> user id
    unordered_map<int, int> current;   // task id -> current priority
    // (priority, task id), largest first; an entry is stale unless it matches current[task id]
    priority_queue<pair<int, int>> heap;

public:
    TaskManager(vector<vector<int>>& tasks) {
        for (auto& t : tasks) add(t[0], t[1], t[2]);
    }

    void add(int userId, int taskId, int priority) {
        owner[taskId] = userId;
        current[taskId] = priority;
        heap.push({priority, taskId});
    }

    void edit(int taskId, int newPriority) {
        current[taskId] = newPriority;
        heap.push({newPriority, taskId});
    }

    void rmv(int taskId) {
        owner.erase(taskId);
        current.erase(taskId);
    }

    int execTop() {
        while (!heap.empty()) {
            pair<int, int> top = heap.top();
            heap.pop();
            auto it = current.find(top.second);
            if (it != current.end() && it->second == top.first) {
                int userId = owner[top.second];
                owner.erase(top.second);
                current.erase(top.second);
                return userId;
            }
        }
        return -1;
    }
};
