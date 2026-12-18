function initAnalyticsCharts(weeklyData, categoryData) {
    const categoryNames = {
        Work: 'Робота',
        Study: 'Навчання',
        Personal: 'Особисте',
        Other: 'Інше'
    };

    const weeklyCtx = document.getElementById('weeklyChart');
    if (weeklyCtx) {
        const ctx = weeklyCtx.getContext('2d');
        const gradient = ctx.createLinearGradient(0, 0, 0, 240);
        gradient.addColorStop(0, '#2563eb');
        gradient.addColorStop(1, '#93c5fd');

        new Chart(weeklyCtx, {
            type: 'bar',
            data: {
                labels: Object.keys(weeklyData),
                datasets: [{
                    label: 'Виконано',
                    data: Object.values(weeklyData),
                    backgroundColor: gradient,
                    borderRadius: 8,
                    borderSkipped: false,
                    maxBarThickness: 38
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: { display: false }
                },
                scales: {
                    x: {
                        grid: { display: false },
                        border: { display: false }
                    },
                    y: {
                        beginAtZero: true,
                        border: { display: false },
                        grid: { color: '#f1f5f9' },
                        ticks: { stepSize: 1, precision: 0 }
                    }
                }
            }
        });
    }

    const catCtx = document.getElementById('categoryChart');
    if (catCtx) {
        const translatedLabels = Object.keys(categoryData).map(k => categoryNames[k] || k);

        new Chart(catCtx, {
            type: 'doughnut',
            data: {
                labels: translatedLabels,
                datasets: [{
                    data: Object.values(categoryData),
                    backgroundColor: ['#2563eb', '#0ea5e9', '#10b981', '#94a3b8'],
                    borderWidth: 3,
                    borderColor: '#ffffff',
                    hoverOffset: 6
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                cutout: '72%',
                plugins: {
                    legend: {
                        position: 'bottom',
                        labels: {
                            usePointStyle: true,
                            pointStyle: 'circle',
                            padding: 16,
                            font: { size: 12, weight: '600' }
                        }
                    }
                }
            }
        });
    }
}
