#include <unordered_map>
#include <vector>
using namespace std;

class TaskManager {
    unordered_map<int, int> owner;     // task id -> user id
    unordered_map<int, int> current;   // task id -> current priority

public:
    TaskManager(vector<vector<int>>& tasks) {
        for (auto& t : tasks) add(t[0], t[1], t[2]);
    }

    void add(int userId, int taskId, int priority) {
        owner[taskId] = userId;
        current[taskId] = priority;
    }

    void edit(int taskId, int newPriority) {
        current[taskId] = newPriority;
    }

    void rmv(int taskId) {
        owner.erase(taskId);
        current.erase(taskId);
    }

    int execTop() {
        int best = -1, bestPriority = -1;
        for (auto& [taskId, priority] : current) {
            // A higher priority wins; on a tie, the higher task id wins.
            bool better = priority > bestPriority || (priority == bestPriority && taskId > best);
            if (better) {
                best = taskId;
                bestPriority = priority;
            }
        }
        if (best == -1) return -1;
        int user = owner[best];
        owner.erase(best);
        current.erase(best);
        return user;
    }
};
