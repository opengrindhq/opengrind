package com.example.clinic.repository;

import java.time.DayOfWeek;
import java.util.List;

import org.springframework.data.jpa.repository.JpaRepository;

import com.example.clinic.model.WorkingHours;

public interface WorkingHoursRepository extends JpaRepository<WorkingHours, Long> {

    List<WorkingHours> findByDoctorIdAndDayOfWeekOrderByStartTime(Long doctorId, DayOfWeek dayOfWeek);
}
